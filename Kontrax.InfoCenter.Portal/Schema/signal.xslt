<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
<xsl:output method="html" encoding="utf-8" indent="yes" />

<xsl:template name="formatDate">
	<xsl:param name="dateTime" />
	<xsl:variable name="date" select="substring-before($dateTime, 'T')" />
	<xsl:variable name="year" select="substring-before($date, '-')" />
	<xsl:variable name="month" select="substring-before(substring-after($date, '-'), '-')" />
	<xsl:variable name="day" select="substring-after(substring-after($date, '-'), '-')" />
	<xsl:value-of select="concat($day, '.', $month, '.', $year)" />
</xsl:template>

<xsl:template name="formatTime">
	<xsl:param name="dateTime" />
	<xsl:value-of select="substring(substring-after($dateTime, 'T'),0,9)" />
</xsl:template>

  <xsl:template match="/">
    <xsl:text disable-output-escaping='yes'>&lt;!DOCTYPE html></xsl:text>
    <html>
		<head>
			<title>Сигнал</title>
			<meta charset='utf-8'/> 
			<style>
				fieldset {
					-moz-border-bottom-colors: none;
					-moz-border-left-colors: none;
					-moz-border-right-colors: none;
					-moz-border-top-colors: none;
					border-bottom-left-radius: 5px;
					border-bottom-right-radius: 5px;
					border-color: #E5E5E5;
					border-image: none;
					border-style: solid;
					border-width: 12px 1px 1px;
					padding: 10px;
				}			
				
				legend {
					border: 1px solid #E5E5E5;
					padding: 3px 10px;
				}		
				
				h1{
					font-size: 14px;
					font-weight: bold;
				}
				
				h2{
					font-size: 12px;
					font-weight: bold;
					width:200px;
					padding:5px;
				}	
				
				body{
					font-size: 12px;
					font-weight: bold;
					font-family: Arial, Helvetica, Tahoma;
					width: 700px;
					margin:0 auto;
				}			
				
				th{
					text-align:left;
					padding-right: 5px;
					font-size: 12px;
					font-weight:normal;
					font-style: italic;
					border: 1px black solid;
					width: 150px;
				}

				td{
					border: 1px black solid;
					min-width: 150px;
				}
				
				table{
					cellspacing: 10px;
					width: 100%;
				}
				
				p{
					margin:1px;
				}
				
				.comment{
					font-size: 11px;
					font-style: italic;
					font-weight:normal;
				}						
				
			</style>
		</head>
		<body>

			<div style="margin:0 auto; text-align:center; width: 500px">
				<h1>СИГНАЛ от КОНТАКТЕН ЦЕНТЪР</h1>
			</div>
			
			<table>
				<tbody>
					<tr>
						<th>Рег. №</th>
						<td colspan="3"><xsl:value-of select="//@ClerkID"/>
						&#160;/&#160;
							<xsl:call-template name="formatDate">
									<xsl:with-param name="dateTime" select="//@ClerkTimestamp" />
								</xsl:call-template>
								&#160;
								<xsl:call-template name="formatTime">
									<xsl:with-param name="dateTime" select="//@ClerkTimestamp" />
								</xsl:call-template>						
						</td>
					</tr>				
					<tr>
						<th>№ в КЦ</th>
						<td><xsl:value-of select="//@ID"/></td>
						<th>Подаден на:</th>
						<td>
							<xsl:call-template name="formatDate">
									<xsl:with-param name="dateTime" select="//@Timestamp" />
								</xsl:call-template>
								&#160;
								<xsl:call-template name="formatTime">
									<xsl:with-param name="dateTime" select="//@comment()" />
								</xsl:call-template>						
						</td>
					</tr>
				</tbody>
			</table>

			<table>
				<tbody>
					<tr>
						<th>Регистриран от</th>
						<td><xsl:value-of select="//Submitter/UserName"/></td>
						<th>Брой прикачени файлове</th>
						<td><xsl:value-of select="//AttachedDocuments"/></td>
					</tr>
					<tr>
						<th>Срок за приключване</th>
						<td><xsl:value-of select="//Script/@MeanResolveDays"/> дни</td>
					</tr>
				</tbody>
			</table>			

			<table>
				<tbody>
					<tr>
						<th>Категория</th>
						<td><xsl:value-of select="//Category/@Code"/></td>
						<td><xsl:value-of select="//Category"/></td>
					</tr>
					
					<tr>
						<th>Тип</th>
						<td><xsl:value-of select="//Script/@Code"/></td>
						<td><xsl:value-of select="//Script"/></td>
					</tr>	
				</tbody>
			</table>
			
			<h2>Описание на проблема:</h2>
			<table>
				<tbody>
					<tr>
						<th>Относно</th>
						<td><xsl:value-of select="//Subject"/></td>
					</tr>
					
					<tr>
						<th>Пълно описание</th>
						<td><xsl:value-of disable-output-escaping="yes" select="//Description"/></td>
					</tr>					
				</tbody>
			</table>
			<h2>Данни от въпросник:</h2>
			<table style="border:1px black solid;">
				<tbody>
				<xsl:if test="not(//Survey)">
					<tr>
						<td>Няма</td>
					</tr>
				</xsl:if>
				<xsl:for-each select="//Survey/Result">
					<tr>
						<td style="border:0px; font-weight:normal"><xsl:value-of disable-output-escaping="yes" select="Question"/></td>
						<td style="border:0px; font-weight:normal"><xsl:value-of select="Answer"/></td>
					</tr>
				</xsl:for-each>
				</tbody>
			</table>			
			<hr/>
			<h2>Адрес на сигнала:</h2>
			<table>
				<tbody>
					<tr>
						<th>В район</th>
						<td><xsl:value-of select="//Address/District"/></td>
						<td style="border:0px"/>
					</tr>
					
					<tr>
						<th>Вид маркиране</th>
						<td>
							<xsl:choose>
								<xsl:when test="//Address/TypeOfFigure = 0">Маркер</xsl:when>
								<xsl:when test="//Address/TypeOfFigure = 1">Линия</xsl:when>
								<xsl:when test="//Address/TypeOfFigure = 2">Фигура</xsl:when>																
							</xsl:choose>
						</td>
						<xsl:if test="(//Address/TypeOfFigure = 1) or (//Address/TypeOfFigure = 2)">
							<td class="comment">При маркиране чрез „Линия“ или „Фигура“ може да видите пълния контур чрез „ Преглед на оригинален сигнал“. <strong>Адресът „По карта“ е САМО началната точка на контура.</strong></td>
						</xsl:if>						
					</tr>
          <tr>
            <td colspan="3">
              <img src=" data:image/png;base64,{//Address/StaticMap}"/>
            </td>
          </tr>

          <tr>
            <th>Координати</th>
            <td>
              <xsl:value-of select="//Coordinates/Lattitude"/>;<xsl:value-of select="//Coordinates/Longtitude"/>
            </td>
          </tr>

          <tr>
						<th>По карта:</th>
						<td colspan="2"><xsl:value-of select="//Address/Approximate"/></td>
					</tr>
					
					<tr>
						<th>Уточнен:</th>
						<td colspan="2">
							<xsl:if test="//Address/City">
								<xsl:value-of select="//Address/City"/> 
							</xsl:if>
							<xsl:if test="//Address/Neighbourhood">
								кв.:<xsl:value-of select="//Address/Neighbourhood"/> 
							</xsl:if>
							<xsl:if test="//Address/Street">
								Ул./бул.:<xsl:value-of select="//Address/Street"/> <xsl:value-of select="//Address/StreetNo"/> 
							</xsl:if>
							<xsl:if test="//Address/Block">
								Бл.<xsl:value-of select="//Address/Block"/> 
							</xsl:if>						
							<xsl:if test="//Address/Entrance">
								Вх.:<xsl:value-of select="//Address/Entrance"/> 
							</xsl:if>
							<xsl:if test="//Address/Floor">
								Ет.:<xsl:value-of select="//Address/Floor"/> 
							</xsl:if>
							<xsl:if test="//Address/Apartment">
								Ап.:<xsl:value-of select="//Address/Apartment"/>
							</xsl:if>
						</td>
					</tr>															
				</tbody>
			</table>

			<hr/>
			<h2>Подаден от:</h2>
			<table>
				<tbody>
					<tr>
						<th>Имена</th>
						<td colspan="2"><xsl:value-of select="//Submitter/Name"/></td>
					</tr>

					<tr>
						<th>От телефон:</th>
						<td><xsl:value-of select="//Submitter/Phone"/>&#160;</td>
						<td style="border:0px;"/>
					</tr>					
					
					<tr>
						<th>Телефон за връзка</th>
						<td><xsl:value-of select="//Submitter/NotificationPhone"/>&#160;</td>
						<td style="border:0px;"/>						
					</tr>					
					
					<tr>
						<th>Ел. поща</th>
						<td colspan="2"><xsl:value-of select="//Submitter/Email"/>&#160;</td>
					</tr>					
				</tbody>
			</table>
			
			<div style="margin:0 auto; text-align:center; width: 500px; padding-top:20px;">
				<xsl:element name="a">
					<xsl:attribute name="href">
						<xsl:value-of select="//DisplayLink"/>
					</xsl:attribute>
					<xsl:text>Преглед на оригинален сигнал</xsl:text>
				</xsl:element>
			</div>
		
		</body>	
    </html>
  </xsl:template>
</xsl:stylesheet>
